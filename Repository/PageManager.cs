using System;
using System.Collections.Generic;
using System.Windows.Forms;

public class PageManager : IDisposable
{

  private readonly Dictionary<string, Func<UserControl>> _factories = new();
  private readonly Dictionary<string, UserControl> _pages = new();
  private readonly MainForm _form;
  private string? currentpage;

  public PageManager(MainForm form)
  {
    _form = form;
  }

  public void Register(string name, Func<UserControl> factory)
  {
    if(!_factories.TryAdd(name, factory))
    {
      throw new InvalidOperationException($"Page '{name}' is already registered.");
    }
  }

  public void Navigate(string name)
  {
    if (currentpage == name)
      return;
    

    if(!_pages.TryGetValue(name, out var page))
    {
      if(!_factories.TryGetValue(name, out var factory))
      {
        throw new KeyNotFoundException($"Page '{name}' is not registered.");
      }

      page = factory();

      if (page == null)
      {
        throw new InvalidOperationException($"Factory for page '{name}' returned null.");
      }

      _pages.Add(name, page);
      
    }

    _form.Controls.Clear();
    _form.Controls.Add(page);



    currentpage = name;
  }
  
  public void Remove(string name)
  {
    if(name == currentpage)
    {
      throw new InvalidOperationException("Can not remove page that Open");
    }
    if(_pages.Remove(name, out var page))
    {
      page.Dispose();
    }
  }
  
  public void Dispose()
  {
    foreach (var page in _pages.Values)
    {
      page.Dispose();
    }
    _pages.Clear();
    
  }
}