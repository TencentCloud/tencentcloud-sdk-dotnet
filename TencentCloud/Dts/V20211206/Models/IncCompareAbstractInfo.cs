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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class IncCompareAbstractInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>增量起始位点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartPosition")]
        public string StartPosition{ get; set; }

        /// <summary>
        /// <p>增量当前位点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentPosition")]
        public string CurrentPosition{ get; set; }

        /// <summary>
        /// <p>已校验行数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckedRecord")]
        public ulong? CheckedRecord{ get; set; }

        /// <summary>
        /// <p>不一致行数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiffRecord")]
        public ulong? DiffRecord{ get; set; }

        /// <summary>
        /// <p>不一致表的数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiffTable")]
        public ulong? DiffTable{ get; set; }

        /// <summary>
        /// <p>时间范围增量校验起始时间，Unix 秒级时间戳</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartPositionTime")]
        public long? StartPositionTime{ get; set; }

        /// <summary>
        /// <p>时间范围增量校验当前进度时间，Unix 秒级时间戳</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentPositionTime")]
        public long? CurrentPositionTime{ get; set; }

        /// <summary>
        /// <p>跳过校验记录数：无主键表等场景未校验的记录数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnavailableRecord")]
        public long? UnavailableRecord{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartPosition", this.StartPosition);
            this.SetParamSimple(map, prefix + "CurrentPosition", this.CurrentPosition);
            this.SetParamSimple(map, prefix + "CheckedRecord", this.CheckedRecord);
            this.SetParamSimple(map, prefix + "DiffRecord", this.DiffRecord);
            this.SetParamSimple(map, prefix + "DiffTable", this.DiffTable);
            this.SetParamSimple(map, prefix + "StartPositionTime", this.StartPositionTime);
            this.SetParamSimple(map, prefix + "CurrentPositionTime", this.CurrentPositionTime);
            this.SetParamSimple(map, prefix + "UnavailableRecord", this.UnavailableRecord);
        }
    }
}

