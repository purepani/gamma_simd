namespace Library

open System.Numerics
open System


module Say =
    let gamma2d (meas: float32[][], reference: float32[][]) =
        let m = meas.AsSpan()
        let r = reference.AsSpan()
        let m_v = Vector4
