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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class AvatarTimbreInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 音色 Key。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimbreKey")]
        public string TimbreKey{ get; set; }

        /// <summary>
        /// 音色名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimbreName")]
        public string TimbreName{ get; set; }

        /// <summary>
        /// 音色描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimbreDesc")]
        public string TimbreDesc{ get; set; }

        /// <summary>
        /// 音色试听样例 URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimbreSample")]
        public string TimbreSample{ get; set; }

        /// <summary>
        /// 音色性别，male:男音，femal:女音。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimbreGender")]
        public string TimbreGender{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TimbreKey", this.TimbreKey);
            this.SetParamSimple(map, prefix + "TimbreName", this.TimbreName);
            this.SetParamSimple(map, prefix + "TimbreDesc", this.TimbreDesc);
            this.SetParamSimple(map, prefix + "TimbreSample", this.TimbreSample);
            this.SetParamSimple(map, prefix + "TimbreGender", this.TimbreGender);
        }
    }
}

