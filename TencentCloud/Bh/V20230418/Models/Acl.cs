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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class Acl : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>访问权限ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>访问权限名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>是否开启磁盘映射</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowDiskRedirect")]
        public bool? AllowDiskRedirect{ get; set; }

        /// <summary>
        /// <p>是否开启剪贴板文件上行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowClipFileUp")]
        public bool? AllowClipFileUp{ get; set; }

        /// <summary>
        /// <p>是否开启剪贴板文件下行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowClipFileDown")]
        public bool? AllowClipFileDown{ get; set; }

        /// <summary>
        /// <p>是否开启剪贴板文本（目前含图片）上行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowClipTextUp")]
        public bool? AllowClipTextUp{ get; set; }

        /// <summary>
        /// <p>是否开启剪贴板文本（目前含图片）下行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowClipTextDown")]
        public bool? AllowClipTextDown{ get; set; }

        /// <summary>
        /// <p>是否开启文件传输上传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowFileUp")]
        public bool? AllowFileUp{ get; set; }

        /// <summary>
        /// <p>文件传输上传大小限制（预留参数，暂未启用）</p><p>单位：Byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFileUpSize")]
        public ulong? MaxFileUpSize{ get; set; }

        /// <summary>
        /// <p>是否开启文件传输下载</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowFileDown")]
        public bool? AllowFileDown{ get; set; }

        /// <summary>
        /// <p>文件传输下载大小限制（预留参数，暂未启用）</p><p>单位：Byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFileDownSize")]
        public ulong? MaxFileDownSize{ get; set; }

        /// <summary>
        /// <p>是否允许任意账号登录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowAnyAccount")]
        public bool? AllowAnyAccount{ get; set; }

        /// <summary>
        /// <p>关联的用户列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserSet")]
        public User[] UserSet{ get; set; }

        /// <summary>
        /// <p>关联的用户组列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroupSet")]
        public Group[] UserGroupSet{ get; set; }

        /// <summary>
        /// <p>关联的资产列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceSet")]
        public Device[] DeviceSet{ get; set; }

        /// <summary>
        /// <p>关联的资产组列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceGroupSet")]
        public Group[] DeviceGroupSet{ get; set; }

        /// <summary>
        /// <p>关联的账号列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountSet")]
        public string[] AccountSet{ get; set; }

        /// <summary>
        /// <p>关联的高危命令模板列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmdTemplateSet")]
        public CmdTemplate[] CmdTemplateSet{ get; set; }

        /// <summary>
        /// <p>是否开启 RDP 磁盘映射文件上传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowDiskFileUp")]
        public bool? AllowDiskFileUp{ get; set; }

        /// <summary>
        /// <p>是否开启 RDP 磁盘映射文件下载</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowDiskFileDown")]
        public bool? AllowDiskFileDown{ get; set; }

        /// <summary>
        /// <p>是否开启 rz sz 文件上传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowShellFileUp")]
        public bool? AllowShellFileUp{ get; set; }

        /// <summary>
        /// <p>是否开启 rz sz 文件下载</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowShellFileDown")]
        public bool? AllowShellFileDown{ get; set; }

        /// <summary>
        /// <p>是否开启 SFTP 文件删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowFileDel")]
        public bool? AllowFileDel{ get; set; }

        /// <summary>
        /// <p>访问权限生效时间，如:&quot;2021-09-22T00:00:00+00:00&quot;<br>生效、失效时间不填则访问权限长期有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidateFrom")]
        public string ValidateFrom{ get; set; }

        /// <summary>
        /// <p>访问权限失效时间，如:&quot;2021-09-23T00:00:00+00:00&quot;<br>生效、失效时间不填则访问权限长期有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidateTo")]
        public string ValidateTo{ get; set; }

        /// <summary>
        /// <p>访问权限状态，1 - 已生效，2 - 未生效，3 - 已过期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>所属部门的信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Department")]
        public Department Department{ get; set; }

        /// <summary>
        /// <p>是否允许使用访问串，默认允许</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowAccessCredential")]
        public bool? AllowAccessCredential{ get; set; }

        /// <summary>
        /// <p>关联的数据库高危命令列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ACTemplateSet")]
        public ACTemplate[] ACTemplateSet{ get; set; }

        /// <summary>
        /// <p>关联的白命令命令</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WhiteCmds")]
        public string[] WhiteCmds{ get; set; }

        /// <summary>
        /// <p>是否允许记录键盘</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowKeyboardLogger")]
        public bool? AllowKeyboardLogger{ get; set; }

        /// <summary>
        /// <p>关联的应用资产列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppAssetSet")]
        public AppAsset[] AppAssetSet{ get; set; }

        /// <summary>
        /// <p>权限类型 0-默认普通权限 1-工单权限,2-权限工单权限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclType")]
        public ulong? AclType{ get; set; }

        /// <summary>
        /// <p>权限所属工单id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TicketId")]
        public string TicketId{ get; set; }

        /// <summary>
        /// <p>权限所属工单名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TicketName")]
        public string TicketName{ get; set; }

        /// <summary>
        /// <p>访问串有效期最大时长，秒数，允许使用访问串时需大于0且必须为86400整数倍</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAccessCredentialDuration")]
        public ulong? MaxAccessCredentialDuration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "AllowDiskRedirect", this.AllowDiskRedirect);
            this.SetParamSimple(map, prefix + "AllowClipFileUp", this.AllowClipFileUp);
            this.SetParamSimple(map, prefix + "AllowClipFileDown", this.AllowClipFileDown);
            this.SetParamSimple(map, prefix + "AllowClipTextUp", this.AllowClipTextUp);
            this.SetParamSimple(map, prefix + "AllowClipTextDown", this.AllowClipTextDown);
            this.SetParamSimple(map, prefix + "AllowFileUp", this.AllowFileUp);
            this.SetParamSimple(map, prefix + "MaxFileUpSize", this.MaxFileUpSize);
            this.SetParamSimple(map, prefix + "AllowFileDown", this.AllowFileDown);
            this.SetParamSimple(map, prefix + "MaxFileDownSize", this.MaxFileDownSize);
            this.SetParamSimple(map, prefix + "AllowAnyAccount", this.AllowAnyAccount);
            this.SetParamArrayObj(map, prefix + "UserSet.", this.UserSet);
            this.SetParamArrayObj(map, prefix + "UserGroupSet.", this.UserGroupSet);
            this.SetParamArrayObj(map, prefix + "DeviceSet.", this.DeviceSet);
            this.SetParamArrayObj(map, prefix + "DeviceGroupSet.", this.DeviceGroupSet);
            this.SetParamArraySimple(map, prefix + "AccountSet.", this.AccountSet);
            this.SetParamArrayObj(map, prefix + "CmdTemplateSet.", this.CmdTemplateSet);
            this.SetParamSimple(map, prefix + "AllowDiskFileUp", this.AllowDiskFileUp);
            this.SetParamSimple(map, prefix + "AllowDiskFileDown", this.AllowDiskFileDown);
            this.SetParamSimple(map, prefix + "AllowShellFileUp", this.AllowShellFileUp);
            this.SetParamSimple(map, prefix + "AllowShellFileDown", this.AllowShellFileDown);
            this.SetParamSimple(map, prefix + "AllowFileDel", this.AllowFileDel);
            this.SetParamSimple(map, prefix + "ValidateFrom", this.ValidateFrom);
            this.SetParamSimple(map, prefix + "ValidateTo", this.ValidateTo);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "Department.", this.Department);
            this.SetParamSimple(map, prefix + "AllowAccessCredential", this.AllowAccessCredential);
            this.SetParamArrayObj(map, prefix + "ACTemplateSet.", this.ACTemplateSet);
            this.SetParamArraySimple(map, prefix + "WhiteCmds.", this.WhiteCmds);
            this.SetParamSimple(map, prefix + "AllowKeyboardLogger", this.AllowKeyboardLogger);
            this.SetParamArrayObj(map, prefix + "AppAssetSet.", this.AppAssetSet);
            this.SetParamSimple(map, prefix + "AclType", this.AclType);
            this.SetParamSimple(map, prefix + "TicketId", this.TicketId);
            this.SetParamSimple(map, prefix + "TicketName", this.TicketName);
            this.SetParamSimple(map, prefix + "MaxAccessCredentialDuration", this.MaxAccessCredentialDuration);
        }
    }
}

