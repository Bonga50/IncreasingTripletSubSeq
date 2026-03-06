namespace IncreasingTripletSubSeq
{
    public class IncreasingTripletSolution
    {

        public bool IncreasingTriplet(int[] nums)
        {
            int[] indexesVals = new int[3] { nums[nums.Length - 1], nums[nums.Length - 1], nums[nums.Length - 1] };
            int[] indexes = new int[3] { -1, -1, -1 };

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] < indexesVals[0])
                {
                    if (i < indexes[1] || indexes[1]==-1)
                    {
                        indexesVals[0] = nums[i];
                        indexes[0] = i;
                    }
                    
                }
                else if (nums[i] < indexesVals[1] && nums[i] > indexesVals[0])
                {
                    if (i < indexes[2] || indexes[2]==-1)
                    {
                        indexesVals[1] = nums[i];
                        indexes[1] = i;
                    }
                   
                }
                else if ((nums[i] > indexesVals[2] && nums[i] > indexesVals[1]) || (nums[i] == indexesVals[2] && indexes[1]<i))
                {
                    indexesVals[2] = nums[i];
                    indexes[2] = i;
                }

            }

            if (indexes[0] < indexes[1] && indexes[1] < indexes[2]) {
                return true;
            }
            

            return false;
        }

        public bool IncreasingTripletV2(int[] nums)
        {
            int first = nums.Max();
            int second = nums.Max();

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] <= first)
                {
                    first = nums[i];
                }else if (nums[i] <= second)
                {
                    second = nums[i];
                }
                else
                {
                    return true;
                }

            }

            

            return false;
        }
    }
}
