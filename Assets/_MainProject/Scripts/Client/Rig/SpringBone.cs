using UnityEngine;

namespace Game.Client.Rig
{
    /// <summary>
    /// Xương lò xo bậc 2 cho tóc sau và vạt áo (docs/A0_KY_THUAT.md §1, §7).
    /// Tóc/vạt rủ thẳng xuống (0, -1); trong Unity góc dương quay ngược chiều kim đồng hồ (đưa đầu rủ sang +X),
    /// nên khi chạy về phía trước (vận tốc cục bộ dương), tóc/vạt hất ra sau bằng góc âm: -heSo × vận tốc.
    /// </summary>
    public sealed class SpringBone : MonoBehaviour
    {
        private const float MaxStepDt = 0.05f;
        private const float IdleSwayAmplitude = 2.2f;
        private const float IdleSwayFrequency = 2.1f;

        private Transform _root;
        private float _doCung = 60f;
        private float _giamChan = 8f;
        private float _heSo = 12f;
        private float _gioiHan = 35f;

        private Vector3 _lastRootPos;
        private bool _hasLastPos;
        private float _angle;
        private float _angularVelocity;
        private float _idlePhase;

        /// <summary>Khởi tạo xương lò xo theo gốc nhân vật và thông số lò xo-giảm chấn.</summary>
        public void Init(Transform root, float doCung = 60f, float giamChan = 8f, float heSo = 12f, float gioiHan = 35f)
        {
            _root = root;
            _doCung = doCung;
            _giamChan = giamChan;
            _heSo = heSo;
            _gioiHan = Mathf.Abs(gioiHan);
            _angle = 0f;
            _angularVelocity = 0f;
            _idlePhase = (GetInstanceID() & 0xFF) * 0.17f;

            if (_root != null)
            {
                _lastRootPos = _root.position;
                _hasLastPos = true;
            }
            else
            {
                _hasLastPos = false;
            }
        }

        private void LateUpdate()
        {
            if (_root == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0.00001f)
            {
                return;
            }

            Vector3 currentPos = _root.position;
            if (!_hasLastPos)
            {
                _lastRootPos = currentPos;
                _hasLastPos = true;
                return;
            }

            float worldVx = (currentPos.x - _lastRootPos.x) / dt;
            _lastRootPos = currentPos;

            float facing = _root.lossyScale.x < 0f ? -1f : 1f;
            float forwardVx = worldVx * facing;

            // Đung đưa nhẹ khi đứng yên, giảm dần khi đang chạy nhanh.
            float idleWeight = Mathf.Clamp01(1f - Mathf.Abs(forwardVx) * 0.5f);
            float idleSway = Mathf.Sin(Time.time * IdleSwayFrequency + _idlePhase) * IdleSwayAmplitude * idleWeight;

            // Dấu âm theo A0 §1 & §7: chạy tới → góc âm (chiều kim đồng hồ) hất đầu rủ ra phía sau.
            float targetAngle = Mathf.Clamp(-_heSo * forwardVx + idleSway, -_gioiHan, _gioiHan);

            float simDt = Mathf.Min(dt, MaxStepDt);
            float accel = _doCung * (targetAngle - _angle) - _giamChan * _angularVelocity;
            _angularVelocity += accel * simDt;
            _angle += _angularVelocity * simDt;
            _angle = Mathf.Clamp(_angle, -_gioiHan, _gioiHan);

            transform.localEulerAngles = new Vector3(0f, 0f, _angle);
        }
    }
}
