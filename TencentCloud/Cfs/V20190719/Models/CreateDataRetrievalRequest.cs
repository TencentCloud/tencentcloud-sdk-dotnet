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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class CreateDataRetrievalRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文件系统实例 ID，通过查询文件系统 DescribeCfsFileSystems 获取 示例值：cfs-xxxxxx</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// <p>数据检索名称 示例值：DataDive</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataRetrievalName")]
        public string DataRetrievalName{ get; set; }

        /// <summary>
        /// <p>聚合检索条件 示例值：from entries|where size &gt;4096</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompoundCondition")]
        public string CompoundCondition{ get; set; }

        /// <summary>
        /// <p>列表检索条件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryCondition")]
        public string QueryCondition{ get; set; }

        /// <summary>
        /// <p>数据检索按月重复，每月1-31号，选择一天，每月将在这一天自动创建快照；例如1 代表1号；与DayOfWeek二选一 示例值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfMonth")]
        public string DayOfMonth{ get; set; }

        /// <summary>
        /// <p>数据检索重复日期，星期一到星期日。 1代表星期一、7代表星期天，与DayOfMonth，二选一 示例值：2,3</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfWeek")]
        public string DayOfWeek{ get; set; }

        /// <summary>
        /// <p>重复时间点,0-23，小时 示例值：1,3,5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hour")]
        public string Hour{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "DataRetrievalName", this.DataRetrievalName);
            this.SetParamSimple(map, prefix + "CompoundCondition", this.CompoundCondition);
            this.SetParamSimple(map, prefix + "QueryCondition", this.QueryCondition);
            this.SetParamSimple(map, prefix + "DayOfMonth", this.DayOfMonth);
            this.SetParamSimple(map, prefix + "DayOfWeek", this.DayOfWeek);
            this.SetParamSimple(map, prefix + "Hour", this.Hour);
        }
    }
}

