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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ParamValueConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>参数配置来源</p><p>取值范围：[0, 2]</p><p>默认值：1</p><p>用户指定数据来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamValueSource")]
        public long? ParamValueSource{ get; set; }

        /// <summary>
        /// <p>用户指定数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixedValue")]
        public FixedValue FixedValue{ get; set; }

        /// <summary>
        /// <p>系统参数来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemVariable")]
        public SystemVariable SystemVariable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ParamValueSource", this.ParamValueSource);
            this.SetParamObj(map, prefix + "FixedValue.", this.FixedValue);
            this.SetParamObj(map, prefix + "SystemVariable.", this.SystemVariable);
        }
    }
}

