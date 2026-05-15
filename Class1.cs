using System;

public interface IName
{
	public string GetName();
}

public interface INumber
{
    public string GetNumber();
}

public class Person : IName , INumber
{
	public string GetName()
{
	return "Person";

}
public string GetNumber()
	{
	return "09111111111";
	}
}
public class Student : Person , IName　
{
   public string GetName()
	{
		return "Student";
	}
}
