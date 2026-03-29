import logging
from datetime import datetime, timezone
from pathlib import Path

from lxml import etree

from job_scraper.config import settings
from job_scraper.models import ScrapedJob

logger = logging.getLogger(__name__)


def generate_xml(jobs: list[ScrapedJob], output_path: str | None = None) -> str:
    """Generate Indeed-compatible XML feed from scraped jobs.

    Returns the path to the generated XML file.
    """
    output_dir = Path(settings.xml_output_dir)
    output_dir.mkdir(parents=True, exist_ok=True)

    if output_path is None:
        date_str = datetime.now().strftime("%Y%m%d")
        output_path = str(output_dir / f"job_feed_{date_str}.xml")

    root = etree.Element("source")
    etree.SubElement(root, "publisher").text = "ITJobCafe"
    etree.SubElement(root, "publisherurl").text = "https://www.itjobcafe.com"
    etree.SubElement(root, "lastBuildDate").text = datetime.now(
        timezone.utc
    ).strftime("%a, %d %b %Y %H:%M:%S GMT")

    for job in jobs:
        job_el = etree.SubElement(root, "job")
        etree.SubElement(job_el, "title").text = job.title
        etree.SubElement(job_el, "date").text = (
            job.posted_at.strftime("%a, %d %b %Y %H:%M:%S GMT")
            if job.posted_at
            else datetime.now(timezone.utc).strftime("%a, %d %b %Y %H:%M:%S GMT")
        )
        etree.SubElement(job_el, "referencenumber").text = job.job_reference
        etree.SubElement(job_el, "url").text = job.url
        etree.SubElement(job_el, "company").text = job.company
        etree.SubElement(job_el, "city").text = job.city
        etree.SubElement(job_el, "state").text = job.state
        etree.SubElement(job_el, "zip").text = job.zip_code

        desc_el = etree.SubElement(job_el, "description")
        desc_el.text = etree.CDATA(job.description) if job.description else ""

        etree.SubElement(job_el, "salary").text = job.salary
        etree.SubElement(job_el, "jobtype").text = job.job_type

    tree = etree.ElementTree(root)
    tree.write(
        output_path,
        xml_declaration=True,
        encoding="utf-8",
        pretty_print=True,
    )

    logger.info("Generated XML feed with %d jobs at %s", len(jobs), output_path)
    return output_path
