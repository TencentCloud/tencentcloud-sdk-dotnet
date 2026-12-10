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

    public class EvaluationDatasetDetailedStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据集名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetName")]
        public string DatasetName{ get; set; }

        /// <summary>
        /// 数据集索引，从1开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetIndex")]
        public long? DatasetIndex{ get; set; }

        /// <summary>
        /// 评测状态，和ObjevalEvent保持一致
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatasetName", this.DatasetName);
            this.SetParamSimple(map, prefix + "DatasetIndex", this.DatasetIndex);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

