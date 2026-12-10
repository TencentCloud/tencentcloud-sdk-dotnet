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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class CheckUpdateInstanceResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否允许变配操作
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowUpdate")]
        public bool? AllowUpdate{ get; set; }

        /// <summary>
        /// 不允许变配的原因
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrMsg")]
        public string ErrMsg{ get; set; }

        /// <summary>
        /// 是否需要设置分片迁移并发相关参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedSetShards")]
        public bool? NeedSetShards{ get; set; }

        /// <summary>
        /// 是否需要开启置放群组异步任务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableScheduleRecoverGroupTask")]
        public bool? EnableScheduleRecoverGroupTask{ get; set; }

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
            this.SetParamSimple(map, prefix + "AllowUpdate", this.AllowUpdate);
            this.SetParamSimple(map, prefix + "ErrMsg", this.ErrMsg);
            this.SetParamSimple(map, prefix + "NeedSetShards", this.NeedSetShards);
            this.SetParamSimple(map, prefix + "EnableScheduleRecoverGroupTask", this.EnableScheduleRecoverGroupTask);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

