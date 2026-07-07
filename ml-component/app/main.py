from fastapi import FastAPI

app = FastAPI()

@app.get("/")
def root():
    return {"status": "ml-component is running"}