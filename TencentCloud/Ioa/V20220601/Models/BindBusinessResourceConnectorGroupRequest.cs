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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class BindBusinessResourceConnectorGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>要绑定连接器的业务资源id，创建时候响应会返回，修改调用端自己获取传递</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public long? ServiceId{ get; set; }

        /// <summary>
        /// <p>业务资源要绑定的连接器 ID，可通过查询连接器分组列表接口获取，或在控制台查看</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectorGroupId")]
        public string ConnectorGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ConnectorGroupId", this.ConnectorGroupId);
        }
    }
}

