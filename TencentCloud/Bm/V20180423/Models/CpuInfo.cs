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

namespace TencentCloud.Bm.V20180423.Models
{
    using System.Collections.Generic;

    public class CpuInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// CPU的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuId")]
        public ulong? CpuId{ get; set; }

        /// <summary>
        /// CPU型号描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuDescription")]
        public string CpuDescription{ get; set; }

        /// <summary>
        /// 机型序列
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Series")]
        public ulong? Series{ get; set; }

        /// <summary>
        /// 支持的RAID方式，0：有RAID卡，1：没有RAID卡
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainRaidCard")]
        public ulong?[] ContainRaidCard{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CpuId", this.CpuId);
            this.SetParamSimple(map, prefix + "CpuDescription", this.CpuDescription);
            this.SetParamSimple(map, prefix + "Series", this.Series);
            this.SetParamArraySimple(map, prefix + "ContainRaidCard.", this.ContainRaidCard);
        }
    }
}

