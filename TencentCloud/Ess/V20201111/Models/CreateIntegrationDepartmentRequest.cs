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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class CreateIntegrationDepartmentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 执行本接口操作的员工信息。
        /// 注: `在调用此接口时，请确保指定的员工已获得组织架构管理权限，并具备接口传入的相应资源的数据权限。`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public UserInfo Operator{ get; set; }

        /// <summary>
        /// 部门名称，最大长度为50个字符。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeptName")]
        public string DeptName{ get; set; }

        /// <summary>
        /// 代理企业和员工的信息。 在集团企业代理子企业操作的场景中，需设置此参数。在此情境下，ProxyOrganizationId（子企业的组织ID）为必填项。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Agent")]
        public Agent Agent{ get; set; }

        /// <summary>
        /// 电子签父部门ID。
        /// 注：`如果同时指定了ParentDeptId与ParentDeptOpenId参数，系统将优先使用ParentDeptId。当二者都未指定时，创建的新部门将自动填充至根节点部门下。`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentDeptId")]
        public string ParentDeptId{ get; set; }

        /// <summary>
        /// 第三方平台中父部门ID。
        /// 注：`如果同时指定了ParentDeptId与ParentDeptOpenId参数，系统将优先使用ParentDeptId。当二者都未指定时，创建的新部门将自动填充至根节点部门下。`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentDeptOpenId")]
        public string ParentDeptOpenId{ get; set; }

        /// <summary>
        /// 客户系统部门ID，最大长度为64个字符。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeptOpenId")]
        public string DeptOpenId{ get; set; }

        /// <summary>
        /// 排序号，支持设置的数值范围为1~30000。同一父部门下，排序号越大，部门顺序越靠前。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderNo")]
        public ulong? OrderNo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Operator.", this.Operator);
            this.SetParamSimple(map, prefix + "DeptName", this.DeptName);
            this.SetParamObj(map, prefix + "Agent.", this.Agent);
            this.SetParamSimple(map, prefix + "ParentDeptId", this.ParentDeptId);
            this.SetParamSimple(map, prefix + "ParentDeptOpenId", this.ParentDeptOpenId);
            this.SetParamSimple(map, prefix + "DeptOpenId", this.DeptOpenId);
            this.SetParamSimple(map, prefix + "OrderNo", this.OrderNo);
        }
    }
}

