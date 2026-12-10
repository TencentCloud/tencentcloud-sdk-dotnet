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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class NotAllowReason : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否创建的成员。true-是、false-否；成员不是创建的成员不允许删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCreateMember")]
        public bool? IsCreateMember{ get; set; }

        /// <summary>
        /// <p>成员删除许可。true-开启、false-关闭；成员删除许可关闭时不允许删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletionPermission")]
        public bool? DeletionPermission{ get; set; }

        /// <summary>
        /// <p>是否可信服务委派管理员。true-是、false-否；成员是可信服务委派管理员不允许删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAssignManager")]
        public bool? IsAssignManager{ get; set; }

        /// <summary>
        /// <p>是否主体管理员。true-是、false-否；成员是主体管理员不允许删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAuthManager")]
        public bool? IsAuthManager{ get; set; }

        /// <summary>
        /// <p>是否共享资源管理员。true-是、false-否；成员是共享资源管理员不允许删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShareManager")]
        public bool? IsShareManager{ get; set; }

        /// <summary>
        /// <p>成员是否设置了操作审批。true-是、false-否；成员设置了操作审批时不允许删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateProcess")]
        public bool? OperateProcess{ get; set; }

        /// <summary>
        /// <p>是否允许解除成员财务权限。true-是、false-否；成员不能解除财务权限时不允许删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingPermission")]
        public bool? BillingPermission{ get; set; }

        /// <summary>
        /// <p>存在的资源列表。账号存在资源时不允许删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExistResources")]
        public string[] ExistResources{ get; set; }

        /// <summary>
        /// <p>检测失败的资源列表。账号有资源检测失败时不允许删除。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectFailedResources")]
        public string[] DetectFailedResources{ get; set; }

        /// <summary>
        /// <p>是否部署身份中心权限。部署权限不允许删除</p><p>枚举值：</p><ul><li>true： 是</li><li>false： 否</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CICRoleConfig")]
        public bool? CICRoleConfig{ get; set; }

        /// <summary>
        /// <p>是否同步身份中心用户。同步用户不允许删除</p><p>枚举值：</p><ul><li>true： 是</li><li>false： 否</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CICUserConfig")]
        public bool? CICUserConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsCreateMember", this.IsCreateMember);
            this.SetParamSimple(map, prefix + "DeletionPermission", this.DeletionPermission);
            this.SetParamSimple(map, prefix + "IsAssignManager", this.IsAssignManager);
            this.SetParamSimple(map, prefix + "IsAuthManager", this.IsAuthManager);
            this.SetParamSimple(map, prefix + "IsShareManager", this.IsShareManager);
            this.SetParamSimple(map, prefix + "OperateProcess", this.OperateProcess);
            this.SetParamSimple(map, prefix + "BillingPermission", this.BillingPermission);
            this.SetParamArraySimple(map, prefix + "ExistResources.", this.ExistResources);
            this.SetParamArraySimple(map, prefix + "DetectFailedResources.", this.DetectFailedResources);
            this.SetParamSimple(map, prefix + "CICRoleConfig", this.CICRoleConfig);
            this.SetParamSimple(map, prefix + "CICUserConfig", this.CICUserConfig);
        }
    }
}

