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
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class VariableFieldRef : AbstractModel
    {
        
        /// <summary>
        /// <p>引用的环境级 Secret 字段路径。</p><p>参数格式：cloudbase.env.secrets.&lt;NAME&gt;，例如 cloudbase.env.secrets.DB_PASSWORD。</p><p>入参限制：Secret 名称 &lt;NAME&gt; 长度为 2~64 字节，须以大写字母开头，仅支持大写字母、数字与下划线（正则 ^[A-Z][A-Z0-9_]{1,63}$），不支持多级子路径或通配符。</p>
        /// </summary>
        [JsonProperty("FieldPath")]
        public string FieldPath{ get; set; }

        /// <summary>
        /// <p>是否为可选引用。false 表示必需引用，创建或更新函数时校验目标 Secret 必须存在；true 表示可选引用，写入时不校验存在性，运行期目标 Secret 不存在时跳过注入。</p><p>默认值：false</p><p>未指定 FieldPath 时不允许将 Optional 设为 true。</p>
        /// </summary>
        [JsonProperty("Optional")]
        public bool? Optional{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FieldPath", this.FieldPath);
            this.SetParamSimple(map, prefix + "Optional", this.Optional);
        }
    }
}

