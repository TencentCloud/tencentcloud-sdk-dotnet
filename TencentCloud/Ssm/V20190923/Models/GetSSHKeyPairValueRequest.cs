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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class GetSSHKeyPairValueRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>凭据名称，此凭据只能为SSH密钥对凭据类型。</p><p>读取本人凭据时，SecretName 与 SSHKeyId 至少填写一项；读取其他账号分享的凭据时，必须填写 SecretName。两者同时填写时须对应同一凭据。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>密钥对ID，是云服务器中密钥对的唯一标识。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSHKeyId")]
        public string SSHKeyId{ get; set; }

        /// <summary>
        /// <p>凭据所属账号的 AppId。</p><p>默认值：0</p><p>读取其他账号分享的凭据时，填写分享方的 AppId，并同时传入 SecretName；需满足分享授权及相关账号关系要求。不传、传 0 或传入当前账号 AppId 时，读取当前账号的凭据。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretOwnerAppId")]
        public ulong? SecretOwnerAppId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "SSHKeyId", this.SSHKeyId);
            this.SetParamSimple(map, prefix + "SecretOwnerAppId", this.SecretOwnerAppId);
        }
    }
}

