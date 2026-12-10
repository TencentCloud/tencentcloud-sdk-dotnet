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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ImageRegistryConnectivityTaskResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>检查结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnDetectMessage")]
        public string ConnDetectMessage{ get; set; }

        /// <summary>
        /// <p>检查状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnDetectStatus")]
        public string ConnDetectStatus{ get; set; }

        /// <summary>
        /// <p>失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailReason")]
        public string FailReason{ get; set; }

        /// <summary>
        /// <p>主机Quuid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// <p>排查解决方案</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Solution")]
        public string Solution{ get; set; }

        /// <summary>
        /// <p>主机Uuid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConnDetectMessage", this.ConnDetectMessage);
            this.SetParamSimple(map, prefix + "ConnDetectStatus", this.ConnDetectStatus);
            this.SetParamSimple(map, prefix + "FailReason", this.FailReason);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "Solution", this.Solution);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
        }
    }
}

