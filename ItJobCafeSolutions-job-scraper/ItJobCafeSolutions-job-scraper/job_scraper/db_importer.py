import logging
from datetime import datetime

import pyodbc
#makes the jobs collected by the scraper and imports them into the SQL Server table

from job_scraper.config import settings
from job_scraper.models import ScrapedJob

logger = logging.getLogger(__name__)

INSERT_SQL = """
INSERT INTO [dbo].[tbl_JobMaster]
    (Title, Company, BriefInfo, City, State, Zip, Url,
     SourceID, POSTED_AT, PUBLISHED, Job_reference, ITJCFLAG)
VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, GETDATE(), ?, 1)
"""

DEDUP_SQL = """
SELECT ID FROM [dbo].[tbl_JobMaster]
WHERE Job_reference = ? AND SourceID = ?
"""


def import_jobs(jobs: list[ScrapedJob]) -> tuple[int, int]:
    """Insert scraped jobs into tbl_JobMaster.

    Returns (inserted_count, skipped_count).
    """
    conn = pyodbc.connect(settings.db_connection_string)
    cursor = conn.cursor()

    inserted = 0
    skipped = 0

    batch: list[ScrapedJob] = []
    for job in jobs:
        batch.append(job)
        if len(batch) >= settings.db_batch_size:
            ins, skip = _insert_batch(cursor, batch)
            inserted += ins
            skipped += skip
            batch.clear()
            conn.commit()

    if batch:
        ins, skip = _insert_batch(cursor, batch)
        inserted += ins
        skipped += skip
        conn.commit()

    cursor.close()
    conn.close()

    logger.info(
        "DB import complete: %d inserted, %d skipped (duplicates)",
        inserted,
        skipped,
    )
    return inserted, skipped


def _insert_batch(
    cursor: pyodbc.Cursor, batch: list[ScrapedJob]
) -> tuple[int, int]:
    inserted = 0
    skipped = 0

    for job in batch:
        # Check for duplicates
        cursor.execute(DEDUP_SQL, (job.job_reference, settings.source_id))
        if cursor.fetchone():
            skipped += 1
            continue

        posted_at = job.posted_at or datetime.utcnow()

        cursor.execute(
            INSERT_SQL,
            (
                job.title[:200],
                job.company[:200],
                job.brief_info[:2000],
                job.city[:100],
                job.state[:50],
                job.zip_code[:20],
                job.url[:500],
                settings.source_id,
                posted_at,
                job.job_reference[:100],
            ),
        )
        inserted += 1

    return inserted, skipped
