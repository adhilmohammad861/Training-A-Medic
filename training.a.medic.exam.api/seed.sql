INSERT INTO kpis ("Id", "Name", "CreatedAt") VALUES
  ('a1b2c3d4-0001-0001-0001-000000000001', 'Patient Assessment', NOW()),
  ('a1b2c3d4-0002-0002-0002-000000000002', 'Airway Management', NOW()),
  ('a1b2c3d4-0003-0003-0003-000000000003', 'Trauma Response', NOW())
ON CONFLICT ("Id") DO NOTHING;

INSERT INTO training_centers ("Id", "Name", "CreatedAt") VALUES
  ('b2c3d4e5-0001-0001-0001-000000000001', 'Alpha Medical Training Center', NOW())
ON CONFLICT ("Id") DO NOTHING;

INSERT INTO questions ("Id", "KpiId", "TrainingCenterId", "Content", "Difficulty", "AnswerOptions", "ScoreCriteria", "Status", "CreatedAt", "UpdatedAt", "UpdatedAt")
VALUES
  (
    gen_random_uuid(),
    'a1b2c3d4-0001-0001-0001-000000000001',
    'b2c3d4e5-0001-0001-0001-000000000001',
    'A patient presents with altered consciousness and irregular breathing. What is your first priority action?',
    'medium',
    '[{"id":1,"text":"Check blood pressure"},{"id":2,"text":"Open and secure the airway"},{"id":3,"text":"Administer oxygen immediately"},{"id":4,"text":"Call for backup"}]',
    '{"correctAnswerId":2,"maxScore":10,"passingScore":7}',
    'approved', NOW(), NOW()
  ),
  (
    gen_random_uuid(),
    'a1b2c3d4-0002-0002-0002-000000000002',
    'b2c3d4e5-0001-0001-0001-000000000001',
    'Which technique is used to open the airway in a trauma patient where cervical spine injury is suspected?',
    'hard',
    '[{"id":1,"text":"Head-tilt chin-lift"},{"id":2,"text":"Jaw thrust maneuver"},{"id":3,"text":"Nasopharyngeal airway insertion"},{"id":4,"text":"Oropharyngeal airway insertion"}]',
    '{"correctAnswerId":2,"maxScore":10,"passingScore":8}',
    'approved', NOW(), NOW()
  ),
  (
    gen_random_uuid(),
    'a1b2c3d4-0003-0003-0003-000000000003',
    'b2c3d4e5-0001-0001-0001-000000000001',
    'What is the correct order of priorities in the primary survey (ABCDE approach)?',
    'easy',
    '[{"id":1,"text":"Airway, Breathing, Circulation, Disability, Exposure"},{"id":2,"text":"Breathing, Airway, Circulation, Disability, Exposure"},{"id":3,"text":"Circulation, Airway, Breathing, Disability, Exposure"},{"id":4,"text":"Disability, Breathing, Airway, Circulation, Exposure"}]',
    '{"correctAnswerId":1,"maxScore":5,"passingScore":4}',
    'approved', NOW(), NOW()
  );
