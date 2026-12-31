/*
 * Copyright (c) 2018 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

using System.Net;
using System.Text;
using TencentCloud.Common;
using TencentCloud.Common.Profile;

namespace TencentCloud.Tests
{
    [TestClass]
    public sealed class ErrorResponseTest
    {
        private sealed class StubHandler : HttpMessageHandler
        {
            private readonly HttpStatusCode statusCode;
            private readonly string body;

            public StubHandler(HttpStatusCode statusCode, string body)
            {
                this.statusCode = statusCode;
                this.body = body;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                HttpResponseMessage response = new HttpResponseMessage(statusCode)
                {
                    Content = new StringContent(body, Encoding.UTF8, "text/plain")
                };
                return Task.FromResult(response);
            }
        }

        [TestMethod]
        public async Task NonOkStatusReportsResponseBody()
        {
            var cred = new Credential
            {
                SecretId = "test-secret-id",
                SecretKey = "test-secret-key"
            };
            var httpProfile = new HttpProfile
            {
                ReqMethod = HttpProfile.REQ_POST,
                Endpoint = "cvm.tencentcloudapi.com",
                Timeout = 10
            };
            var clientProfile = new ClientProfile
            {
                SignMethod = ClientProfile.SIGN_TC3SHA256,
                HttpProfile = httpProfile
            };
            var client = new TencentCloud.Common.CommonClient("cvm", "2017-03-12", cred, "ap-guangzhou", clientProfile);
            client.HttpClient = new HttpClient(new StubHandler(HttpStatusCode.BadGateway, "{\"error\":\"bad gateway\"}"));

            var ex = await Assert.ThrowsExceptionAsync<TencentCloudSDKException>(
                () => client.CallAsync<object>(new CommonRequest("{}"), "DescribeInstances"));

            Assert.IsTrue(ex.Message.Contains("invalid http status: BadGateway"), ex.Message);
            Assert.IsTrue(ex.Message.Contains("{\"error\":\"bad gateway\"}"), ex.Message);
        }
    }
}
