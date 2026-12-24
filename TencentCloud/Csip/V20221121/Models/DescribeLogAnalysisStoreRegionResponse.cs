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

    public class DescribeLogAnalysisStoreRegionResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>存储地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoreRegion")]
        public string StoreRegion{ get; set; }

        /// <summary>
        /// <p>是否允许变更</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedChangeRegion")]
        public bool? AllowedChangeRegion{ get; set; }

        /// <summary>
        /// <p>是否变更中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChangePending")]
        public bool? ChangePending{ get; set; }

        /// <summary>
        /// <p>下次允许变更时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextChangeTime")]
        public string NextChangeTime{ get; set; }

        /// <summary>
        /// <p>备份过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupExpireTime")]
        public string BackupExpireTime{ get; set; }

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
            this.SetParamSimple(map, prefix + "StoreRegion", this.StoreRegion);
            this.SetParamSimple(map, prefix + "AllowedChangeRegion", this.AllowedChangeRegion);
            this.SetParamSimple(map, prefix + "ChangePending", this.ChangePending);
            this.SetParamSimple(map, prefix + "NextChangeTime", this.NextChangeTime);
            this.SetParamSimple(map, prefix + "BackupExpireTime", this.BackupExpireTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

