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

    public class ModifyPullStreamStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 配置 ID 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigIds")]
        public string[] ConfigIds{ get; set; }

        /// <summary>
        /// 目标状态。0无效，2正在运行，4暂停。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ConfigIds.", this.ConfigIds);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

