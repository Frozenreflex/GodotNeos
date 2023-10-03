#ifdef GODOTCULL

#if GODOTCULL == 0
	render_mode cull_disabled;
#endif
#if GODOTCULL == 1
	render_mode cull_front;
#endif
#if GODOTCULL == 2
	render_mode cull_back;
#endif

#endif

#ifdef GODOTBLEND

#if GODOTBLEND == 0
	render_mode blend_disabled;
#endif
#if GODOTBLEND == 1 || GODOTBLEND == 2 || GODOTBLEND == 3
	render_mode blend_mix;
#endif
#if GODOTBLEND == 4
	render_mode blend_add;
#endif
#if GODOTBLEND == 5
	render_mode blend_multiply;
#endif

#endif

#ifdef GODOTZWRITE

#if GODOTZWRITE == 0
    render_mode depth_draw_opaque;
#endif
#if GODOTZWRITE == 1
    render_mode depth_draw_never;
#endif

#endif