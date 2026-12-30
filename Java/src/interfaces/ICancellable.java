package interfaces;

import model.Result;

public interface ICancellable {
    boolean coTheHuy();
    Result<Boolean> huyDatPhong(String lyDo);
}
