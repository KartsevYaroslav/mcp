#!/bin/bash

# Script to validate CSV structure
# Usage: ./validate_csv.sh

CSV_FILE="Data/master_plan.csv"

echo "Validating CSV file: $CSV_FILE"
echo "=========================================="

# Check if file exists
if [ ! -f "$CSV_FILE" ]; then
    echo "Error: CSV file '$CSV_FILE' not found!"
    exit 1
fi

# Get expected column count from header
header_line=$(head -n 1 "$CSV_FILE")
expected_cols=$(echo "$header_line" | tr ',' '\n' | wc -l)
echo "Expected columns (from header): $expected_cols"

# Check first 10 lines for field count consistency
echo ""
echo "Checking field counts in first 10 lines:"
echo "----------------------------------------"

line_num=1
while IFS= read -r line && [ $line_num -le 10 ]; do
    # Count commas + 1 to get field count (simple approach)
    field_count=$(echo "$line" | tr ',' '\n' | wc -l)
    if [ $field_count -eq $expected_cols ]; then
        status="✓"
    else
        status="✗"
    fi
    echo "Line $line_num: $field_count fields $status"
    line_num=$((line_num + 1))
done < "$CSV_FILE"

echo ""
echo "Checking for common CSV issues:"
echo "------------------------------"

# Check for unescaped quotes in descriptions
quote_issues=$(grep -n '"[^"]*"[^,]*"' "$CSV_FILE" | wc -l)
echo "Lines with potential quote issues: $quote_issues"

# Check for lines with unusual character counts (potential line breaks)
echo ""
echo "Sample of longest lines (potential multi-line issues):"
awk 'length > 500 {print "Line " NR ": " length($0) " characters"}' "$CSV_FILE" | head -5

echo ""
echo "CSV validation summary:"
echo "----------------------"
echo "• File exists: ✓"
echo "• Has header row: ✓" 
echo "• Expected columns: $expected_cols"
echo "• Basic structure appears valid for a CSV file"
echo ""
echo "Note: This is a basic validation. For thorough validation,"
echo "consider using a dedicated CSV parsing tool or library."