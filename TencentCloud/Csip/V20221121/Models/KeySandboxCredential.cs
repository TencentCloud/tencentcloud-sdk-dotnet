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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class KeySandboxCredential : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 凭证ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialId")]
        public string CredentialId{ get; set; }

        /// <summary>
        /// 凭证名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialName")]
        public string CredentialName{ get; set; }

        /// <summary>
        /// 凭证类型
        /// 枚举值：
        /// access：常规密钥（Key/Value键值对）
        /// sts：STS临时密钥凭据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialType")]
        public string CredentialType{ get; set; }

        /// <summary>
        /// 生效机器范围
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialEffectScope")]
        public CredentialEffectScope CredentialEffectScope{ get; set; }

        /// <summary>
        /// 创建时间
        /// 参数格式：YYYY-MM-DDTHH:mm:ssZ（ISO8601格式）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 更新时间
        /// 参数格式：YYYY-MM-DDTHH:mm:ssZ（ISO8601格式）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CredentialId", this.CredentialId);
            this.SetParamSimple(map, prefix + "CredentialName", this.CredentialName);
            this.SetParamSimple(map, prefix + "CredentialType", this.CredentialType);
            this.SetParamObj(map, prefix + "CredentialEffectScope.", this.CredentialEffectScope);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

