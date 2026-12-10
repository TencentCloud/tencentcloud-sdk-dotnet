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

namespace TencentCloud.Mariadb.V20170312.Models
{
    using System.Collections.Generic;

    public class DescribeDBSyncModeResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 同步模式：0 异步，1 强同步， 2 强同步可退化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public long? SyncMode{ get; set; }

        /// <summary>
        /// 是否有修改流程在执行中：1 是， 0 否。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsModifying")]
        public long? IsModifying{ get; set; }

        /// <summary>
        /// 当前复制方式，0 异步，1 同步
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentSyncMode")]
        public long? CurrentSyncMode{ get; set; }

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
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamSimple(map, prefix + "IsModifying", this.IsModifying);
            this.SetParamSimple(map, prefix + "CurrentSyncMode", this.CurrentSyncMode);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

