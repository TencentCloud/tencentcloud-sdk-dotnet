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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class TruncatePartitioning : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>截取长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public ulong? Width{ get; set; }

        /// <summary>
        /// <p>字段名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldName")]
        public string FieldName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "FieldName", this.FieldName);
        }
    }
}

