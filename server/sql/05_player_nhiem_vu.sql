CREATE TABLE IF NOT EXISTS player_unlock (
  player_id BIGINT NOT NULL,
  feature_id VARCHAR(64) NOT NULL,
  PRIMARY KEY (player_id, feature_id),
  FOREIGN KEY (player_id) REFERENCES player(player_id)
) ENGINE=InnoDB;
