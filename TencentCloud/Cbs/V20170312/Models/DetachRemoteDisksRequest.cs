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

namespace TencentCloud.Cbs.V20170312.Models
{
    using System.Collections.Generic;

    public class DetachRemoteDisksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>指定从特定CVM实例上卸载单副本SSD硬盘。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>一个或多个将要卸载的单副本SSD硬盘ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteDiskIds")]
        public string[] RemoteDiskIds{ get; set; }

        /// <summary>
        /// <p>强制解挂，内部使用。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceDetach")]
        public bool? ForceDetach{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "RemoteDiskIds.", this.RemoteDiskIds);
            this.SetParamSimple(map, prefix + "ForceDetach", this.ForceDetach);
        }
    }
}

