
public static class Trees
{
    /// <summary>
    /// Given a sorted list, create a balanced Binary Search Tree.
    /// </summary>
    public static BinarySearchTree CreateTreeFromSortedList(int[] sortedNumbers)
    {
        var bst = new BinarySearchTree();

        InsertMiddle(sortedNumbers, 0, sortedNumbers.Length - 1, bst);

        return bst;
    }

    /// <summary>
    /// Recursively inserts the middle values into the BST
    /// to create a balanced tree.
    /// </summary>
    private static void InsertMiddle(
        int[] sortedNumbers,
        int first,
        int last,
        BinarySearchTree bst)
    {
        // Base case: No values remain to insert.
        if (first > last)
        {
            return;
        }

        // Find the middle index.
        int middle = first + (last - first) / 2;

        // Insert the middle value into the BST.
        bst.Insert(sortedNumbers[middle]);

        // Recursively insert the left half.
        InsertMiddle(sortedNumbers, first, middle - 1, bst);

        // Recursively insert the right half.
        InsertMiddle(sortedNumbers, middle + 1, last, bst);
    }
}
