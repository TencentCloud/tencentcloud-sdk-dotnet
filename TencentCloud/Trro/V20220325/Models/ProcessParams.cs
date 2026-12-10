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

namespace TencentCloud.Trro.V20220325.Models
{
    using System.Collections.Generic;

    public class ProcessParams : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>标注处理模式，预留字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>标注档位</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Edition")]
        public string Edition{ get; set; }

        /// <summary>
        /// <p>产出类型清单，取值由标注模式定义</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputList")]
        public string[] OutputList{ get; set; }

        /// <summary>
        /// <p>通用扩展参数，json格式字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraParams")]
        public string ExtraParams{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Edition", this.Edition);
            this.SetParamArraySimple(map, prefix + "OutputList.", this.OutputList);
            this.SetParamSimple(map, prefix + "ExtraParams", this.ExtraParams);
        }
    }
}

