/*
# GamePad Studio — storage tables

1. New Tables
- `game_profiles` (named controller-mapping profiles, optionally tied to a game)
  - `id` (uuid, primary key)
  - `name` (text, not null) — profile display name
  - `game_name` (text, null) — optional game this profile is for
  - `virtual_console` (text, not null) — which console target was chosen (xbox360, ps5, etc.)
  - `mapping` (jsonb, not null) — full button mapping + stick settings (dead zones, sensitivity, inversion)
  - `created_at` (timestamptz, default now)
  - `updated_at` (timestamptz, default now)
- `app_settings` (single-row app state: last selected console, language preference)
  - `id` (text, primary key, always 'app')
  - `last_virtual_console` (text, null)
  - `language` (text, default 'fa')

2. Security
- Enable RLS on both tables.
- Grant SELECT, INSERT, UPDATE, DELETE to `anon` + `authenticated`
  (single-tenant app with no sign-in; data is intentionally shared).
- Four separate CRUD policies per table, `TO anon, authenticated`, USING/WITH CHECK (true)
  because the data is intentionally public per the single-tenant model.
*/

CREATE TABLE IF NOT EXISTS game_profiles (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  name text NOT NULL,
  game_name text,
  virtual_console text NOT NULL DEFAULT 'xinput',
  mapping jsonb NOT NULL DEFAULT '{}'::jsonb,
  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS app_settings (
  id text PRIMARY KEY DEFAULT 'app',
  last_virtual_console text,
  language text NOT NULL DEFAULT 'fa'
);

ALTER TABLE game_profiles ENABLE ROW LEVEL SECURITY;
ALTER TABLE app_settings ENABLE ROW LEVEL SECURITY;

GRANT SELECT, INSERT, UPDATE, DELETE ON game_profiles TO anon, authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON app_settings TO anon, authenticated;

DROP POLICY IF EXISTS "profiles_select" ON game_profiles;
CREATE POLICY "profiles_select" ON game_profiles
  FOR SELECT TO anon, authenticated USING (true);

DROP POLICY IF EXISTS "profiles_insert" ON game_profiles;
CREATE POLICY "profiles_insert" ON game_profiles
  FOR INSERT TO anon, authenticated WITH CHECK (true);

DROP POLICY IF EXISTS "profiles_update" ON game_profiles;
CREATE POLICY "profiles_update" ON game_profiles
  FOR UPDATE TO anon, authenticated USING (true) WITH CHECK (true);

DROP POLICY IF EXISTS "profiles_delete" ON game_profiles;
CREATE POLICY "profiles_delete" ON game_profiles
  FOR DELETE TO anon, authenticated USING (true);

DROP POLICY IF EXISTS "settings_select" ON app_settings;
CREATE POLICY "settings_select" ON app_settings
  FOR SELECT TO anon, authenticated USING (true);

DROP POLICY IF EXISTS "settings_insert" ON app_settings;
CREATE POLICY "settings_insert" ON app_settings
  FOR INSERT TO anon, authenticated WITH CHECK (true);

DROP POLICY IF EXISTS "settings_update" ON app_settings;
CREATE POLICY "settings_update" ON app_settings
  FOR UPDATE TO anon, authenticated USING (true) WITH CHECK (true);

DROP POLICY IF EXISTS "settings_delete" ON app_settings;
CREATE POLICY "settings_delete" ON app_settings
  FOR DELETE TO anon, authenticated USING (true);
