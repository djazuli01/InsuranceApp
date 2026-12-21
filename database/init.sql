CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE TABLE insurance_applications (
        id uuid NOT NULL,
        application_number character varying(50) NOT NULL,
        customer_name character varying(200) NOT NULL,
        product_code character varying(50) NOT NULL,
        premium numeric(18,2) NOT NULL,
        status character varying(30) NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT "PK_insurance_applications" PRIMARY KEY (id),
        CONSTRAINT ck_insurance_applications_premium_positive CHECK (premium > 0),
        CONSTRAINT ck_insurance_applications_status_valid CHECK (status IN ('Submitted', 'Underwriting', 'Approved', 'Rejected'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE TABLE users (
        id uuid NOT NULL,
        username character varying(50) NOT NULL,
        normalized_username character varying(50) NOT NULL,
        password_hash character varying(255) NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT "PK_users" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE TABLE application_images (
        id uuid NOT NULL,
        application_id uuid NOT NULL,
        file_name character varying(255) NOT NULL,
        content_type character varying(100) NOT NULL,
        file_size bigint NOT NULL,
        image_data bytea NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT "PK_application_images" PRIMARY KEY (id),
        CONSTRAINT ck_application_images_file_size CHECK (file_size > 0 AND file_size <= 5242880),
        CONSTRAINT fk_application_images_insurance_applications_application_id FOREIGN KEY (application_id) REFERENCES insurance_applications (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE TABLE refresh_tokens (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        token_hash character varying(128) NOT NULL,
        expires_at timestamp with time zone NOT NULL,
        created_at timestamp with time zone NOT NULL,
        revoked_at timestamp with time zone,
        replaced_by_token_id uuid,
        CONSTRAINT "PK_refresh_tokens" PRIMARY KEY (id),
        CONSTRAINT fk_refresh_tokens_refresh_tokens_replaced_by_token_id FOREIGN KEY (replaced_by_token_id) REFERENCES refresh_tokens (id) ON DELETE SET NULL,
        CONSTRAINT fk_refresh_tokens_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE INDEX ix_application_images_application_id ON application_images (application_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE INDEX ix_insurance_applications_created_at ON insurance_applications (created_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE INDEX ix_insurance_applications_status ON insurance_applications (status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE INDEX ix_insurance_applications_status_created_at ON insurance_applications (status, created_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE UNIQUE INDEX ux_insurance_applications_application_number ON insurance_applications (application_number);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE INDEX ix_refresh_tokens_expires_at ON refresh_tokens (expires_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE INDEX "IX_refresh_tokens_replaced_by_token_id" ON refresh_tokens (replaced_by_token_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE INDEX ix_refresh_tokens_user_id ON refresh_tokens (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE UNIQUE INDEX ux_refresh_tokens_token_hash ON refresh_tokens (token_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    CREATE UNIQUE INDEX ux_users_normalized_username ON users (normalized_username);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261219092940_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261219092940_InitialCreate', '8.0.34');
    END IF;
END $EF$;
COMMIT;

