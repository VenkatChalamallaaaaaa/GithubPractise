from pydantic_settings import BaseSettings
from pydantic import Field
from pathlib import Path


#configurations of everything

class Settings(BaseSettings):
    # Database
    db_server: str = Field(default="localhost", alias="DB_SERVER")
    db_name: str = Field(default="ITJobCafe", alias="DB_NAME")
    db_user: str = Field(default="", alias="DB_USER")
    db_password: str = Field(default="", alias="DB_PASSWORD")

    # Scraping service
    scraping_api_key: str = Field(default="", alias="SCRAPING_API_KEY")
    scraping_service: str = Field(default="scrapingbee", alias="SCRAPING_SERVICE")

    # Job source
    source_id: int = Field(default=70, alias="SOURCE_ID")
    source_name: str = Field(default="Direct Scrape", alias="SOURCE_NAME")

    # Output
    xml_output_dir: str = Field(
        default=str(Path(__file__).parent / "output"), alias="XML_OUTPUT_DIR"
    )

    # Rate limiting
    rate_limit_seconds: float = Field(default=2.0, alias="RATE_LIMIT_SECONDS")
    log_level: str = Field(default="INFO", alias="LOG_LEVEL")

    # Batch size for DB inserts
    db_batch_size: int = Field(default=500, alias="DB_BATCH_SIZE")

    model_config = {
        "env_file": str(Path(__file__).parent / ".env"),
        "env_file_encoding": "utf-8",
        "extra": "ignore",
    }

    @property
    def db_connection_string(self) -> str:
        if self.db_user:
            return (
                f"DRIVER={{ODBC Driver 18 for SQL Server}};"
                f"SERVER={self.db_server};"
                f"DATABASE={self.db_name};"
                f"UID={self.db_user};"
                f"PWD={self.db_password};"
                f"TrustServerCertificate=yes"
            )
        return (
            f"DRIVER={{ODBC Driver 18 for SQL Server}};"
            f"SERVER={self.db_server};"
            f"DATABASE={self.db_name};"
            f"Trusted_Connection=yes;"
            f"TrustServerCertificate=yes"
        )


settings = Settings()
