using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DE6HighHood.Unity
{
    [DisallowMultipleComponent]
    public class MoveBogie : MonoBehaviour
    {
        [Tooltip("Position in local space")]
        public Vector3 Position = Vector3.zero;
    }
}
