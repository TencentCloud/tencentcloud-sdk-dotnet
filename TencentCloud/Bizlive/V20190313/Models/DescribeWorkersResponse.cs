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

namespace TencentCloud.Bizlive.V20190313.Models
{
    using System.Collections.Generic;

    public class DescribeWorkersResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 各个区域的机器情况
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionDetail")]
        public WorkerRegionInfo[] RegionDetail{ get; set; }

        /// <summary>
        /// 空闲机器总数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Idle")]
        public ulong? Idle{ get; set; }

        /// <summary>
        /// 区域个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionNum")]
        public ulong? RegionNum{ get; set; }

        /// <summary>
        /// 唯一请求 ID，每次请求都会返回。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "RegionDetail.", this.RegionDetail);
            this.SetParamSimple(map, prefix + "Idle", this.Idle);
            this.SetParamSimple(map, prefix + "RegionNum", this.RegionNum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

