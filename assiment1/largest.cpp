#include <cstdio>

int main(void)
{

    int num1;
    int num2;
    int num3;

    int largest;

    printf("Enter the three numbers:");
    scanf("%d%d%d",&num1,&num2,&num3);

   largest=num1;

    if(num2>largest)
    {
        largest=num2;
    }
    if(num3>largest)
    {
        largest=num3;
    }
    printf("The largest number is=%d\n",largest);
}