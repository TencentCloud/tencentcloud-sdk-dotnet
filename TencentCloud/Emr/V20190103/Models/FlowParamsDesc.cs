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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class FlowParamsDesc : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>参数key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PKey")]
        public string PKey{ get; set; }

        /// <summary>
        /// <p>参数value</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PValue")]
        public string PValue{ get; set; }

        /// <summary>
        /// <p>提示信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tips")]
        public string Tips{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PKey", this.PKey);
            this.SetParamSimple(map, prefix + "PValue", this.PValue);
            this.SetParamSimple(map, prefix + "Tips", this.Tips);
        }
    }
}

