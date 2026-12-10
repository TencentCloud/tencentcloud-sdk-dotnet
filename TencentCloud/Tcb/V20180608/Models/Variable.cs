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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class Variable : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>变量的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// <p>变量的值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// <p>环境变量引用来源，用于通过 FieldRef 引用环境级 Secret。仅 CBF 云函数环境支持。</p><p>入参限制：与 Value 字段互斥，指定非空 ValueFrom.FieldRef.FieldPath 时 Value 必须为空；单函数最多支持 100 条 Secret 引用，且全部环境变量（字面量与引用声明）规范化 JSON 总大小不超过 32 KiB。</p><p>查询函数（GetFunction）返回结果中，可通过 ValueFrom.FieldRef.FieldPath 是否非空判断该变量是否为引用变量。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueFrom")]
        public VariableValueFrom ValueFrom{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamObj(map, prefix + "ValueFrom.", this.ValueFrom);
        }
    }
}

