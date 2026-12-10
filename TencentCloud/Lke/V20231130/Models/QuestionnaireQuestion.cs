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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class QuestionnaireQuestion : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>问题的序号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public long? Index{ get; set; }

        /// <summary>
        /// <p>问题的内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Question")]
        public string Question{ get; set; }

        /// <summary>
        /// <p>问题类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>是否必选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Required")]
        public bool? Required{ get; set; }

        /// <summary>
        /// <p>问题的选项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Options")]
        public QuestionOption[] Options{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamSimple(map, prefix + "Question", this.Question);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Required", this.Required);
            this.SetParamArrayObj(map, prefix + "Options.", this.Options);
        }
    }
}

