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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class DescribeJudgedDatumScoringDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 选择的模型的名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNames")]
        public string[] ModelNames{ get; set; }

        /// <summary>
        /// 评测集索引，从1开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetIndex")]
        public ulong? DatasetIndex{ get; set; }

        /// <summary>
        /// 该条数据是第几条，从1开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatumIndex")]
        public ulong? DatumIndex{ get; set; }

        /// <summary>
        /// 评测指标名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamArraySimple(map, prefix + "ModelNames.", this.ModelNames);
            this.SetParamSimple(map, prefix + "DatasetIndex", this.DatasetIndex);
            this.SetParamSimple(map, prefix + "DatumIndex", this.DatumIndex);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
        }
    }
}

