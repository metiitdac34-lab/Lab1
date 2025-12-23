#include <cstdio>

int main(void)
{
   int s[6]={1,43,32,5,22,54};

    int even=0;
    int odd=0;

    for(int i=0;i<6;i++)
    {
        if(s[i]%2==0)
        {
           even++;
        }
        else 
        {
            odd++;
        }

    }
    printf("%d\n",even);
    printf("%d\n",odd);
   
}
