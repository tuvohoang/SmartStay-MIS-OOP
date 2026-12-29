package vn.ute.smartstay.domain;

import java.util.Objects;

public abstract class Entity<TId> {
    private final TId id;

    protected Entity(TId id) {
        if (id == null) throw new IllegalArgumentException("ID không được null");
        this.id = id;
    }

    public TId getId() { return id; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        Entity<?> entity = (Entity<?>) o;
        return Objects.equals(id, entity.id);
    }

    @Override
    public int hashCode() {
        return Objects.hash(id);
    }
}
