-- Silme, ekleme ve düzenleme yetkilerini, üyenin aktif/pasif bilgisini ve aidat ödeme gününü ekler.
-- 01_schema.sql ve 02_seed.sql sonrasında yönetici (postgres) rolüyle çalıştırın.
-- Mevcut kayıtları silmez; tekrar çalıştırılabilir.
BEGIN;
ALTER TABLE studio.members ADD COLUMN IF NOT EXISTS is_active boolean NOT NULL DEFAULT true;

-- Haftalık tahsilat raporu ödemenin yapıldığı güne göre toplanır.
ALTER TABLE studio.membership_dues ADD COLUMN IF NOT EXISTS paid_on date;
UPDATE studio.membership_dues SET paid_on = to_date(period || '-01', 'YYYY-MM-DD') WHERE is_paid AND paid_on IS NULL;
CREATE INDEX IF NOT EXISTS membership_dues_paid_on_idx ON studio.membership_dues(paid_on) WHERE is_paid;

GRANT INSERT, UPDATE (name), DELETE ON studio.rooms TO studio_backend;
GRANT INSERT, UPDATE (name), DELETE ON studio.trainers TO studio_backend;
GRANT INSERT, UPDATE (name), DELETE ON studio.lesson_types TO studio_backend;
GRANT UPDATE (is_active), DELETE ON studio.members TO studio_backend;
GRANT DELETE ON studio.sessions TO studio_backend;
GRANT DELETE ON studio.membership_dues TO studio_backend;
GRANT USAGE, SELECT ON SEQUENCE studio.rooms_id_seq, studio.trainers_id_seq, studio.lesson_types_id_seq TO studio_backend;
COMMIT;
