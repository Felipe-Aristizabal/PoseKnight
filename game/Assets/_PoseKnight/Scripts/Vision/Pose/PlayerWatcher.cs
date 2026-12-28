using System;
using PoseKnight.Application.Recognition;
using PoseKnight.Vision.Webcam;
using UnityEngine;

namespace PoseKnight.Vision.Pose
{
    /// <summary>
    /// Leads every camera picture through the networks to the recogniser. The answer takes a few frames, so the
    /// picture waits for it: what this shows is always the picture, the silhouette and the body of one moment.
    /// </summary>
    public sealed class PlayerWatcher : IDisposable
    {
        private readonly IPictureSource _camera;
        private readonly PoseNetwork _pose;
        private readonly SilhouetteNetwork _silhouettes;
        private readonly PictureCutter _cutter;
        private readonly PoseReader _reader;
        private readonly BodyActionSource _body;
        private readonly float[] _answer = new float[PoseReader.PointCount * PoseReader.ValuesPerPoint];
        private readonly JointPoint[] _joints = new JointPoint[MotionWindow.JointCount];
        private readonly RenderTexture _newSilhouette;
        private readonly RenderTexture _silhouette;
        private RenderTexture _newPicture;
        private RenderTexture _picture;
        private bool _hasUnseenPicture;
        private double _arrival;

        public PlayerWatcher(
            IPictureSource camera,
            PoseNetwork pose,
            SilhouetteNetwork silhouettes,
            PictureCutter cutter,
            BodyActionSource body)
        {
            _camera = camera;
            _pose = pose;
            _silhouettes = silhouettes;
            _cutter = cutter;
            _reader = new PoseReader(pose.Aspect);
            _body = body;
            _newSilhouette = silhouettes.CreatePicture();
            _silhouette = silhouettes.CreatePicture();
        }

        /// <summary>The newest picture that the networks have judged, upright.</summary>
        public Texture Picture => _picture;

        /// <summary>Where the player is in this picture.</summary>
        public Texture Silhouette => _silhouette;

        /// <summary>The middle of the player's head in this picture.</summary>
        public JointPoint Head => _reader.Head;

        /// <summary>Seconds from the arrival of a picture to the finished decision about it.</summary>
        public double Delay { get; private set; }

        public void Tick()
        {
            if (_camera.HasNewPicture)
            {
                _hasUnseenPicture = true;
                _arrival = Time.realtimeSinceStartupAsDouble;
            }

            if (_hasUnseenPicture && !_pose.IsBusy)
            {
                _hasUnseenPicture = false;
                Look(_camera.Picture, _arrival);
            }
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_newSilhouette);
            UnityEngine.Object.Destroy(_silhouette);
            UnityEngine.Object.Destroy(_newPicture);
            UnityEngine.Object.Destroy(_picture);
        }

        private async void Look(Texture picture, double time)
        {
            Prepare(picture.width, picture.height);
            _cutter.Copy(picture, _camera.IsUpsideDown, _newPicture);
            _silhouettes.Look(_newPicture, _newSilhouette);
            LookRegion region = _reader.RegionFor((float)picture.width / picture.height);
            if (!await _pose.LookAsync(_newPicture, region, _answer))
            {
                return;
            }

            Graphics.CopyTexture(_newPicture, _picture);
            Graphics.CopyTexture(_newSilhouette, _silhouette);
            if (_reader.TryRead(_answer, region, _joints))
            {
                _body.See(time, _joints);
            }
            else
            {
                _body.SeeNobody(time);
            }

            Delay = Time.realtimeSinceStartupAsDouble - time;
        }

        private void Prepare(int width, int height)
        {
            if (_picture != null && _picture.width == width && _picture.height == height)
            {
                return;
            }

            UnityEngine.Object.Destroy(_newPicture);
            UnityEngine.Object.Destroy(_picture);
            _newPicture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            _picture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        }
    }
}
