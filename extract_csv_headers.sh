#!/bin/bash

# Script to extract headers from master_plan.csv
# Usage: ./extract_csv_headers.sh

CSV_FILE="Data/master_plan.csv"

# Check if the CSV file exists
if [ ! -f "$CSV_FILE" ]; then
    echo "Error: CSV file '$CSV_FILE' not found!"
    exit 1
fi

echo "Extracting headers from: $CSV_FILE"
echo "=========================================="

# Extract the first line (headers)
headers=$(head -n 1 "$CSV_FILE")

# Display headers as a single line
echo "Headers (comma-separated):"
echo "$headers"

echo ""
echo "Headers (numbered list):"
echo "=========================================="

# Split headers by comma and number them
IFS=',' read -ra HEADER_ARRAY <<< "$headers"
counter=1
for header in "${HEADER_ARRAY[@]}"; do
    # Remove any leading/trailing whitespace
    clean_header=$(echo "$header" | sed 's/^[[:space:]]*//;s/[[:space:]]*$//')
    echo "$counter. $clean_header"
    ((counter++))
done

echo ""
echo "Total number of columns: $((counter-1))"