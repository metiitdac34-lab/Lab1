#include <cstdio>

int main(void)
{
   int s[6]={1,43,32,5,22,54};

   int max=0;
    for(int i=0;i<6;i++)
    {
        if(s[i]>max)
        {
            max=s[i];
        
        }

    }
    printf("the max is:%d",max);
}
