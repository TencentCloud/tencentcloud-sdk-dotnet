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

    public class ListSecretVersionIdsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>凭据名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>凭据版本信息列表，包含版本号、创建时间及支持类型的版本标签。</p><p>自定义、云产品及 Redis/MongoDB 凭据的每个版本返回 VersionStages，用于查看 Stage_Current 的绑定。仅返回 Stage_Current。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Versions")]
        public VersionInfo[] Versions{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamArrayObj(map, prefix + "Versions.", this.Versions);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

