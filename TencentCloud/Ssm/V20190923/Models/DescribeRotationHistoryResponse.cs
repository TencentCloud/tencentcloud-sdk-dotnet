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

    public class DescribeRotationHistoryResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>版本号列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionIDs")]
        public string[] VersionIDs{ get; set; }

        /// <summary>
        /// <p>版本号个数，可以给用户展示的版本号个数上限为10个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>凭据对应账号相关信息</p><p>云产品凭据可返回当前、上一及历史轮转版本对应的账号信息。个别版本的账号信息获取失败时可能被跳过；无账号信息时该字段可能不返回。该列表与 VersionIDs 的数量不一定相同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountInfoList")]
        public SecretAccountInfo[] AccountInfoList{ get; set; }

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
            this.SetParamArraySimple(map, prefix + "VersionIDs.", this.VersionIDs);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "AccountInfoList.", this.AccountInfoList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

