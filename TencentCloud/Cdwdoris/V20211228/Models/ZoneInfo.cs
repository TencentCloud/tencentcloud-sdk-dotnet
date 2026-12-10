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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class ZoneInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 可用区名称，例如"ap-guangzhou-1"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 可用区描述信息，例如“广州一区”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// 可用区唯一标记
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// Encrypted
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encrypt")]
        public long? Encrypt{ get; set; }

        /// <summary>
        /// 是否为主力园区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Main")]
        public bool? Main{ get; set; }

        /// <summary>
        /// 0表示未开通容器化，1表示已开通容器化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerEnabled")]
        public long? ContainerEnabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Encrypt", this.Encrypt);
            this.SetParamSimple(map, prefix + "Main", this.Main);
            this.SetParamSimple(map, prefix + "ContainerEnabled", this.ContainerEnabled);
        }
    }
}

