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

    public class EvaluationSetReference : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 评测项ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetId")]
        public string EvaluationSetId{ get; set; }

        /// <summary>
        /// 针对评测项进行了修改的部分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dataset")]
        public SimpleCFSConfig Dataset{ get; set; }

        /// <summary>
        /// 评测项来源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EvaluationSetId", this.EvaluationSetId);
            this.SetParamObj(map, prefix + "Dataset.", this.Dataset);
            this.SetParamSimple(map, prefix + "Source", this.Source);
        }
    }
}

