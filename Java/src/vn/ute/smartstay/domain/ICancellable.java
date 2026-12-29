package vn.ute.smartstay.domain;

import vn.ute.smartstay.common.Result;

public interface ICancellable {
    boolean coTheHuy();
    Result<Boolean> huyDatPhong(String lyDo);
}
