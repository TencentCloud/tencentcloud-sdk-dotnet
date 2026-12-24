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

    public class UnbindVirtualAccountsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Comment: 虚拟组id;Required:true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualGroupId")]
        public long? VirtualGroupId{ get; set; }

        /// <summary>
        /// <p>Comment: 要取消绑定的账户Id集合，这里的Id指的是DescribeLocalAccountsData结构体里返回的Id;Required:true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountIdList")]
        public long?[] AccountIdList{ get; set; }

        /// <summary>
        /// <p>Comment: 要取消绑定的账户(目录MenuId+登录账号UserId)集合，与AccountIdList二选一或并用，查不到的账号会被跳过;Required:false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountUserList")]
        public AccountUserIdItem[] AccountUserList{ get; set; }

        /// <summary>
        /// <p>管理域ID，用于表示管理员当前所处的管辖范围。若企业未进行管理域的划分，可直接传入根域&quot;1&quot;，此时表示针对当前企业的全部设备和账号进行接口CRUD。若企业配置了管理域划分，可结合当前管理员有权限管辖的域，传入对应的域 ID，域 ID 对应数值在页面「系统通用设置」-「管理员及权限」-「管理域列表」-“域ID”列</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainInstanceId")]
        public string DomainInstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VirtualGroupId", this.VirtualGroupId);
            this.SetParamArraySimple(map, prefix + "AccountIdList.", this.AccountIdList);
            this.SetParamArrayObj(map, prefix + "AccountUserList.", this.AccountUserList);
            this.SetParamSimple(map, prefix + "DomainInstanceId", this.DomainInstanceId);
        }
    }
}

