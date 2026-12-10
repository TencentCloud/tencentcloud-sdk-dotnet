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

    public class DeleteUserManagerUserListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>集群用户名列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserNameList")]
        public string[] UserNameList{ get; set; }

        /// <summary>
        /// <p>tke/eks集群id，容器集群传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TkeClusterId")]
        public string TkeClusterId{ get; set; }

        /// <summary>
        /// <p>默认空，容器版传&quot;native&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayStrategy")]
        public string DisplayStrategy{ get; set; }

        /// <summary>
        /// <p>用户组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroupList")]
        public UserAndGroup[] UserGroupList{ get; set; }

        /// <summary>
        /// <p>是否删除家目录，只针对cvm集群</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteHomeDir")]
        public bool? DeleteHomeDir{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "UserNameList.", this.UserNameList);
            this.SetParamSimple(map, prefix + "TkeClusterId", this.TkeClusterId);
            this.SetParamSimple(map, prefix + "DisplayStrategy", this.DisplayStrategy);
            this.SetParamArrayObj(map, prefix + "UserGroupList.", this.UserGroupList);
            this.SetParamSimple(map, prefix + "DeleteHomeDir", this.DeleteHomeDir);
        }
    }
}

