#include <cstdio>

int main(void)
{
  int age;
  int gender;

  printf("Enter your age:");
  scanf("%d",&age);
  printf("Enter your gender:    if male press 1:     if female press 2:\n");
  scanf("%d",&gender);

 if(gender==2)
 {
    if(age>=23)
    {
        printf("female is eligible for driving!!\n");
    }
    else
    {
        printf("Female is not eligible for driving!!\n");
    }
 }
 else if(gender==1)
 {
    if(age>=21)
    {
        printf("male is eligible for driving!!\n");
    }
    else
    {
        printf("male is not eligible for driving!!\n");
    }

 }
 else
 {
    printf("Choose the correct gender 1 or 2");
 }

}