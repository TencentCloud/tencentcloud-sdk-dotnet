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

namespace TencentCloud.Batch.V20170312.Models
{
    using System.Collections.Generic;

    public class OutputMapping : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 源端路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourcePath")]
        public string SourcePath{ get; set; }

        /// <summary>
        /// 目的端路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationPath")]
        public string DestinationPath{ get; set; }

        /// <summary>
        /// 输出映射选项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputMappingOption")]
        public OutputMappingOption OutputMappingOption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourcePath", this.SourcePath);
            this.SetParamSimple(map, prefix + "DestinationPath", this.DestinationPath);
            this.SetParamObj(map, prefix + "OutputMappingOption.", this.OutputMappingOption);
        }
    }
}

