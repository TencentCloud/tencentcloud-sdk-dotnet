/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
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

namespace TencentCloud.Sts.V20180813.Models
{
    using System.Collections.Generic;

    public class AssumeRoleWithSAMLRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// base64 编码的 SAML 断言信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SAMLAssertion")]
        public string SAMLAssertion{ get; set; }

        /// <summary>
        /// 扮演者访问描述名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrincipalArn")]
        public string PrincipalArn{ get; set; }

        /// <summary>
        /// 角色访问描述名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleArn")]
        public string RoleArn{ get; set; }

        /// <summary>
        /// 会话名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleSessionName")]
        public string RoleSessionName{ get; set; }

        /// <summary>
        /// 指定临时访问凭证的有效期，单位：秒，默认 7200 秒，最长可设定有效期为 43200 秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationSeconds")]
        public ulong? DurationSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SAMLAssertion", this.SAMLAssertion);
            this.SetParamSimple(map, prefix + "PrincipalArn", this.PrincipalArn);
            this.SetParamSimple(map, prefix + "RoleArn", this.RoleArn);
            this.SetParamSimple(map, prefix + "RoleSessionName", this.RoleSessionName);
            this.SetParamSimple(map, prefix + "DurationSeconds", this.DurationSeconds);
        }
    }
}

